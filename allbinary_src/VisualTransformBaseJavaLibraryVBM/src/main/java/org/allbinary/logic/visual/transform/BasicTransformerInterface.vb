' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

'
' AllBinary Open License Version 1
' Copyright (c) 2011 AllBinary
' 
' By agreeing to this license you and any business entity you represent are
' legally bound to the AllBinary Open License Version 1 legal agreement.
' 
' You may obtain the AllBinary Open License Version 1 legal agreement from
' AllBinary or the root directory of AllBinary's AllBinary Platform repository.
' 
' Created By: Travis Berthelot
'  
Namespace AllBinary

    Public Interface BasicTransformerInterface
        Inherits CompositeTransformInfoInterface
        Overloads Sub setInputStream(ByVal inputStream_ As InputStream)
        Overloads Sub setURIResolver(ByVal uriResolver As URIResolver)
        Overloads Function getStreamSource() As StreamSource
        Overloads Function getInputStream() As InputStream
        Overloads Function getURIResolver() As URIResolver
        Overloads Function translate(ByVal xmlDocumentStr As String) As String
    End Interface

End Namespace

