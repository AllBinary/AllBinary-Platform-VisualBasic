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

    Public Class BasicArrayListResetablePool
        Inherits AbstractArrayListPool
    

        Public Sub New(ByVal cacheableInterfaceFactoryInterface_ As CacheableInterfaceFactoryInterface)
            MyBase.New(cacheableInterfaceFactoryInterface_)
        
        End Sub
    

        Public Overloads Overrides Sub clear()
        End Sub
    

        Public Overloads Overrides Function remove(ByVal key As Object) As CacheableInterface
        Dim size As Integer = Me.f_buffers.size()
        If size > 0 Then
            Return CType(Me.f_buffers.removeAt(size - 1), CacheableInterface)
        Else
            Return Me.f_cacheableInterfaceFactoryInterface.getInstance(key)
        End If
        End Function
    End Class

End Namespace

