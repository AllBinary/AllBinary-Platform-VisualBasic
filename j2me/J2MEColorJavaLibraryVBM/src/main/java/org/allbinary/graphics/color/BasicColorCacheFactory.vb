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

    Public Class BasicColorCacheFactory
        Public f_hashtable As ABHashtable
        Public Shared f_instance As BasicColorCacheFactory

        Shared Sub New()
            BasicColorCacheFactory.f_instance = New BasicColorCacheFactory()
        End Sub

        Private Sub jfields_BasicColorCacheFactory()
            Me.f_hashtable = StdUtil.getInstance().createHashtable()
        End Sub
    

        Public Shared Overloads Function getInstance() As BasicColorCacheFactory
        Return BasicColorCacheFactory.f_instance
        End Function
    

        Public Sub New()
            Me.jfields_BasicColorCacheFactory()
        End Sub
    

        Public Overridable Overloads Sub add(ByVal basicDefaultColor As BasicColor)
        Me.f_hashtable.put(JR.boxInteger(basicDefaultColor.intValue()), basicDefaultColor)
        End Sub
    

        Public Overridable Overloads Function getAndOrCreate(ByVal integer_ As Object) As BasicColor
        Dim basicColor_ As BasicColor = CType(Me.f_hashtable.[get](integer_), BasicColor)
        If basicColor_ Is Nothing Then
            basicColor_ = BasicColorFactory.getInstance().createInstance(JR.intValue(integer_))
            Me.f_hashtable.put(integer_, basicColor_)
        End If
        Return basicColor_
        End Function
    End Class

End Namespace

