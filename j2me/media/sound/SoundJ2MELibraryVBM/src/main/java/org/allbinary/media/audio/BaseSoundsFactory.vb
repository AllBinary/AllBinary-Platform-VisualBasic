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

    Public Class BaseSoundsFactory
        Implements SoundsFactoryInterface
        Public f_initialized As Boolean

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Sub init()
        End Sub
    

        Public Overridable Overloads Function getSoundInterfaceArray() As Sound()
        Return New Sound((0) - 1) {}
        End Function
    

        Public Overridable Overloads Sub setInitialized(ByVal initialized As Boolean)
        Me.f_initialized = initialized
        End Sub
    

        Public Overridable Overloads Function isInitialized() As Boolean
        Return Me.f_initialized
        End Function

        Private Sub jimpl_SoundsFactoryInterface_init_1() Implements SoundsFactoryInterface.init
            Me.init()
        End Sub

        Private Function jimpl_SoundsFactoryInterface_getSoundInterfaceArray_2() As Sound() Implements SoundsFactoryInterface.getSoundInterfaceArray
            Return Me.getSoundInterfaceArray()
        End Function

        Private Sub jimpl_SoundsFactoryInterface_setInitialized_3(ByVal jp0 As Boolean) Implements SoundsFactoryInterface.setInitialized
            Me.setInitialized(jp0)
        End Sub

        Private Function jimpl_SoundsFactoryInterface_isInitialized_4() As Boolean Implements SoundsFactoryInterface.isInitialized
            Return Me.isInitialized()
        End Function
    End Class

End Namespace

