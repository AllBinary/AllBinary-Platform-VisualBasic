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

    Public Class TransformInfoHttpSearch
        Inherits TransformInfoHttp
    

        Public Sub New(ByVal searchRequest_ As SearchRequest)
            MyBase.New(searchRequest_.getPropertiesHashMap(), searchRequest_.getPageContext())
        
        If searchRequest_.getStoreFront().getName() IsNot Nothing Then
            Me.setStoreName(searchRequest_.getStoreFront().getName())
        Else
            Me.setStoreName(StringUtil.getInstance().f_EMPTY_STRING)
        End If
        Dim dataFileName As String = searchRequest_.getXslFile()
        Me.setTemplateFile(dataFileName)
        End Sub
    

        Public Overloads Function getPath() As String
        Dim stringBuffer As StringMaker = New StringMaker()
        stringBuffer.append(URLGLOBALS.getMainPath())
        stringBuffer.append(FREEBLISKET_PATH_GLOBALS.getInstance().f_XSLPATH)
        stringBuffer.append(Me.getStoreName())
        stringBuffer.append(AbPathData.getInstance().f_SEPARATOR)
        Return JR.toString(stringBuffer)
        End Function
    

        Public Overloads Overrides Function getTemplateFilePath() As AbPath
        Return New AbPath(Me.getPath(), Me.getTemplateFile())
        End Function
    

        Public Overloads Overrides Function getObjectConfigFilePath() As AbPath
        Return New AbPath(Me.getPath(), Me.getObjectConfigFile())
        End Function
    

        Public Overloads Overrides Function getDataFilePath() As AbPath
        Return New AbPath(Me.getPath(), Me.getDataFile())
        End Function
    End Class

End Namespace

