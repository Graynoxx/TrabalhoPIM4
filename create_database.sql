-- Script de criação do banco de dados para TrabalhoPim4

-- Criar tabela de usuários
CREATE TABLE IF NOT EXISTS usuarios (
    id SERIAL PRIMARY KEY,
    nome VARCHAR(100) NOT NULL,
    email VARCHAR(100) UNIQUE NOT NULL,
    senha_hash VARCHAR(255) NOT NULL,
    data_criacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    ativo BOOLEAN DEFAULT TRUE
);

-- Criar índice no email
CREATE INDEX IF NOT EXISTS idx_usuarios_email ON usuarios(email);

-- Criar tabela de chamados
CREATE TABLE IF NOT EXISTS chamados (
    id SERIAL PRIMARY KEY,
    id_usuario INTEGER NOT NULL REFERENCES usuarios(id) ON DELETE CASCADE,
    titulo VARCHAR(200) NOT NULL,
    descricao TEXT NOT NULL,
    categoria VARCHAR(50),
    status VARCHAR(20) DEFAULT 'Aberto',
    data_abertura TIMESTAMP DEFAULT CURRENT_TIMESTAMP,
    data_atualizacao TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Criar índices para chamados
CREATE INDEX IF NOT EXISTS idx_chamados_id_usuario ON chamados(id_usuario);
CREATE INDEX IF NOT EXISTS idx_chamados_status ON chamados(status);

-- Criar tabela de comentários
CREATE TABLE IF NOT EXISTS comentarios (
    id SERIAL PRIMARY KEY,
    id_chamado INTEGER NOT NULL REFERENCES chamados(id) ON DELETE CASCADE,
    id_usuario INTEGER NOT NULL REFERENCES usuarios(id) ON DELETE RESTRICT,
    texto TEXT NOT NULL,
    data_hora TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Criar índice para comentários
CREATE INDEX IF NOT EXISTS idx_comentarios_id_chamado ON comentarios(id_chamado);

-- Criar tabela de anexos
CREATE TABLE IF NOT EXISTS anexos (
    id SERIAL PRIMARY KEY,
    id_chamado INTEGER NOT NULL REFERENCES chamados(id) ON DELETE CASCADE,
    nome_arquivo VARCHAR(255),
    caminho_arquivo VARCHAR(500),
    tipo_mime VARCHAR(100),
    tamanho INTEGER,
    data_upload TIMESTAMP DEFAULT CURRENT_TIMESTAMP
);

-- Criar índice para anexos
CREATE INDEX IF NOT EXISTS idx_anexos_id_chamado ON anexos(id_chamado);

-- Inserir usuário de teste (senha: 123456)
INSERT INTO usuarios (nome, email, senha_hash, ativo)
VALUES ('Administrador', 'admin@trabalhopim4.com', '$2a$11$Yc.Vf8jymWRIoIsNjRvkHe/Xe1Pi3wZh1Rpi0YF.svnQry2t9W4HK', TRUE)
ON CONFLICT (email) DO NOTHING;

-- Inserir alguns chamados de exemplo
INSERT INTO chamados (id_usuario, titulo, descricao, categoria, status)
SELECT 1, 'Problema com impressora', 'A impressora do setor financeiro não está funcionando', 'Técnico', 'Aberto'
WHERE EXISTS (SELECT 1 FROM usuarios WHERE id = 1)
ON CONFLICT DO NOTHING;

INSERT INTO chamados (id_usuario, titulo, descricao, categoria, status)
SELECT 1, 'Solicitação de acesso', 'Preciso de acesso ao sistema de RH', 'Administrativo', 'Em Andamento'
WHERE EXISTS (SELECT 1 FROM usuarios WHERE id = 1)
ON CONFLICT DO NOTHING;
