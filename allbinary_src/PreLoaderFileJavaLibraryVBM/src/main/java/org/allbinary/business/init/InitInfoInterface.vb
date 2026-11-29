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

    Public Interface InitInfoInterface
        Overloads Function isTesting() As Boolean
        Overloads Function getTesting() As String
        Overloads Function getTestHtmlPath() As String
        Overloads Function getMainPath() As String
        Overloads Sub setTesting(ByVal value As String)
        Overloads Sub setTestHtmlPath(ByVal value As AbPath)
        Overloads Sub setMainPath(ByVal value As AbPath)
        Overloads Function isTestingValid(ByVal testing As String) As Boolean
        Overloads Function isTestHtmlPathValid(ByVal value As AbPath) As Boolean
        Overloads Function isMainPathValid(ByVal value As AbPath) As Boolean
    End Interface

End Namespace

