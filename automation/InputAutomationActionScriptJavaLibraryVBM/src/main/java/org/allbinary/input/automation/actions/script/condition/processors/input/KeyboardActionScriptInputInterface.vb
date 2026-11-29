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

    Public Interface KeyboardActionScriptInputInterface
        Inherits ProfileActionScriptInputInterface
        Overloads Function getDelayBetweenKeys() As Integer
        Overloads Function getKeyArray() As Object()
        Overloads Function isPress() As Boolean
        Overloads Function isRelease() As Boolean
        Overloads Function isNormal() As Boolean
        Overloads Sub setPress(ByVal press As Boolean)
        Overloads Sub setRelease(ByVal release As Boolean)
        Overloads Sub setNormal()
        Overloads Function getText() As String
        Overloads Sub setText(ByVal text As String)
        Overloads Sub log()
    End Interface

End Namespace

