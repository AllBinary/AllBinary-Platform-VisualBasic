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

    Public Class SearchRequest
        Inherits AbContext
        Public f_xslFile As String
        Public f_pageName As String
        Public f_contentType As String
        Public f_searchParams As SearchParams
        Public f_storeFront As StoreFrontInterface
    

        Public Sub New(ByVal storeFront As StoreFrontInterface, ByVal searchParams_ As SearchParams, ByVal xslFile As String, ByVal contentType As String, ByVal propertiesHashMap As HashMap, ByVal pageContext As PageContext)
            MyBase.New(propertiesHashMap, pageContext)
        
        Me.f_storeFront = storeFront
        Me.f_searchParams = searchParams_
        Me.f_xslFile = xslFile
        Me.f_pageName = Me.f_pageName
        Me.f_contentType = contentType
        End Sub
    

        Public Overridable Overloads Sub setStoreFront(ByVal storeFront As StoreFrontInterface)
        Me.f_storeFront = storeFront
        End Sub
    

        Public Overridable Overloads Sub setParams(ByVal searchParams_ As SearchParams)
        Me.f_searchParams = searchParams_
        End Sub
    

        Public Overridable Overloads Sub setXslFile(ByVal value As String)
        Me.f_xslFile = value
        End Sub
    

        Public Overridable Overloads Sub setFileBaseName(ByVal value As String)
        Me.f_pageName = value
        End Sub
    

        Public Overridable Overloads Sub setContentType(ByVal value As String)
        Me.f_contentType = value
        End Sub
    

        Public Overridable Overloads Function getStoreFront() As StoreFrontInterface
        Return Me.f_storeFront
        End Function
    

        Public Overridable Overloads Function getParams() As SearchParams
        Return Me.f_searchParams
        End Function
    

        Public Overridable Overloads Function getXslFile() As String
        Return Me.f_xslFile
        End Function
    

        Public Overridable Overloads Function getFileBaseName() As String
        Return Me.f_pageName
        End Function
    

        Public Overridable Overloads Function getContentType() As String
        Return Me.f_contentType
        End Function
    

        Public Overridable Overloads Function getFileBaseNameNode(ByVal document_ As Document) As Node
        Return ModDomHelper.createNameValueNodes(document_, SearchData.f_FILENAME, Me.getFileBaseName())
        End Function
    End Class

End Namespace

