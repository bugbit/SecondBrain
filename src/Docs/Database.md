```mermaid
erDiagram
    App {
        int idApp PK
        int bdVersion
    }

    Categories {
        int idCategory PK
        string name
    }

    Tags {
        int idTag PK
        string name
    }

    Sources {
        int idSource PK
        string url
        int tipoUrl "1=> url, 2=> img, 3=> file"
        string filePath "puede ser null"
        string filePathMarkdown "puede ser null"
        string describeImage "puede ser null"
    }

    Documents {
        int idDocument PK
        string title
        string content
        int idCategory FK
        datetime createdAt
        datetime updatedAt
    }

    DocumentsTags {
        int idDocument PK, FK
        int idTag PK, FK
    }

    DocumentsSouces {
        int idDocument PK, FK
        int idSource PK, FK
    }

    EmbeddingsChunks {
        int idEmbedding PK
        int idDocument FK
        int idSource FK
        vector(1024) embedding
    }

    Documents ||--o{ DocumentsTags: has
    Tags }o..o{ DocumentsTags: is
    Documents ||--|{ Categories: has
    Documents ||--o{ DocumentsSouces: has
    Sources }o..o{ DocumentsSouces: is
    Documents o|--|{ EmbeddingsChunks: has
    Sources o|--|{ EmbeddingsChunks: has

```