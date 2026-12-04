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

    Public Class TableSearchRequest
        Public f_xslFile As String
        Public f_pageName As String
        Public f_contentType As String
        Public f_keywords As String
        Public f_searchParams As SearchParams
    

        Public Sub New(ByVal keywords As String, ByVal searchParams_ As SearchParams, ByVal xslFile As String, ByVal contentType As String)
        Me.f_keywords = keywords
        Me.f_searchParams = searchParams_
        Me.f_xslFile = xslFile
        Me.f_pageName = Me.f_pageName
        Me.f_contentType = contentType
        End Sub
    

        Public Overridable Overloads Sub setKeywords(ByVal value As String)
        Me.f_keywords = value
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
    

        Public Overridable Overloads Function getKeywords() As String
        Return Me.f_keywords
        End Function
    

        Public Overridable Overloads Function getParams() As SearchParams
        Return Me.f_searchParams
        End Function
    

        Public Overridable Overloads Function getXslFile() As String
        Dim path As String = JR.str(URLGLOBALS.getMainPath()) & JR.str(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH) & JR.str(Me.f_xslFile)
        Return path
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

