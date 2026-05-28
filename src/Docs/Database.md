```mermaid
erDiagram
App {
    int bdVersion 
}

Categories {
    int idCategory
    string name
}

Tags {
    int idTag
    string name
}

Documents {
    int idDocument
    string content
    int idCategory   
}

DocumentsTags {
    int idDocument
    int idTag
}

 Documents ||--|{ Categories : contains


```