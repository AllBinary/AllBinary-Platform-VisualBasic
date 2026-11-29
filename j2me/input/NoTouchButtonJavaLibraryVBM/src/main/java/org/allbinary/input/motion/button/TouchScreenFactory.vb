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

    Public Class TouchScreenFactory
        Public f_multiTouch As Boolean
        Public f_touch As Boolean
        Public f_touchScreenType As TouchScreenType
        Public Shared f_SINGLETON As TouchScreenFactory

        Shared Sub New()
            TouchScreenFactory.f_SINGLETON = New TouchScreenFactory()
        End Sub

        Private Sub jfields_TouchScreenFactory()
            Me.f_touchScreenType = TouchScreenTypesFactory.getInstance().f_NOTOUCH
        End Sub
    

        Public Sub New()
            Me.jfields_TouchScreenFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As TouchScreenFactory
        Return TouchScreenFactory.f_SINGLETON
        End Function
    

        Public Overridable Overloads Function isMultiTouch() As Boolean
        Return Me.f_multiTouch
        End Function
    

        Public Overridable Overloads Sub setTouch(ByVal touch As Boolean)
        End Sub
    

        Public Overridable Overloads Function isTouch() As Boolean
        Return Me.f_touch
        End Function
    

        Public Overridable Overloads Function getTouchScreenType() As TouchScreenType
        Return Me.f_touchScreenType
        End Function
    End Class

End Namespace

