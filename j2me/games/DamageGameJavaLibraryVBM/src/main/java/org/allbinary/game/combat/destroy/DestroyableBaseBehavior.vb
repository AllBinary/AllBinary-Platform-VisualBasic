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

    Public Class DestroyableBaseBehavior
        Implements DestroyableInterface
        Public Shared f_instance As DestroyableBaseBehavior

        Shared Sub New()
            DestroyableBaseBehavior.f_instance = New DestroyableBaseBehavior()
        End Sub

        Public Sub New()
        End Sub
    

        Public Shared Overloads Function getInstance() As DestroyableBaseBehavior
        Return DestroyableBaseBehavior.f_instance
        End Function
    

        Public Overridable Overloads Function getName() As String
        Return JR.getClass(Me)
        End Function
    

        Public Overridable Overloads Function isDestroyed() As Boolean
        Throw JR.toThrow(New JException(CommonStrings.getInstance().f_NOT_IMPLEMENTED))
        End Function
    

        Public Overridable Overloads Sub setDestroyed(ByVal destroyed As Boolean)
        End Sub

        Private Function jimpl_DestroyableInterface_isDestroyed_1() As Boolean Implements DestroyableInterface.isDestroyed
            Return Me.isDestroyed()
        End Function

        Private Function jimpl_NamedInterface_getName_1() As String Implements NamedInterface.getName
            Return Me.getName()
        End Function
    End Class

End Namespace

