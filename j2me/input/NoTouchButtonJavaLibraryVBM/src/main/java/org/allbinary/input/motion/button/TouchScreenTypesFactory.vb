' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2025 AllBinary 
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

    Public Class TouchScreenTypesFactory
        Public f_FINGER As TouchScreenType
        Public f_NOTOUCH As TouchScreenType
        Public f_STYLUS As TouchScreenType
        Public f_UNDEFINED As TouchScreenType
        Public Shared f_instance As TouchScreenTypesFactory

        Shared Sub New()
            TouchScreenTypesFactory.f_instance = New TouchScreenTypesFactory()
        End Sub

        Public Sub New()
            Me.jfields_TouchScreenTypesFactory()
        End Sub

        Private Sub jfields_TouchScreenTypesFactory()
            Me.f_FINGER = New TouchScreenType("Finger")
            Me.f_NOTOUCH = New TouchScreenType("No Touch")
            Me.f_STYLUS = New TouchScreenType("Stylus")
            Me.f_UNDEFINED = New TouchScreenType("Undefined")
        End Sub
    

        Public Shared Overloads Function getInstance() As TouchScreenTypesFactory
        Return TouchScreenTypesFactory.f_instance
        End Function
    End Class

End Namespace

