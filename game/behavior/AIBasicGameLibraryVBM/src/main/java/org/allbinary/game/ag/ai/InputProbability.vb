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

    Public Class InputProbability
        Public f_likelyhoodIntegerArray As Object()()
        Public f_repeatLikelyhoodIntegerArray As Object()
        Public f_max As Integer
        Public f_timeDelayHelper As TimeDelayHelper
        Public Shared f_INPUT_PROBABILITY As Object

        Shared Sub New()
            InputProbability.f_INPUT_PROBABILITY = SmallIntegerSingletonFactory.getInstance().getAt(0)
        End Sub
    

        Public Sub New(ByVal likelyhoodIntegerArray As Object()(), ByVal repeatLikelyhoodIntegerArray As Object(), ByVal max As Integer, ByVal timeDelayHelper_ As TimeDelayHelper)
        Me.f_likelyhoodIntegerArray = likelyhoodIntegerArray
        Me.f_repeatLikelyhoodIntegerArray = repeatLikelyhoodIntegerArray
        Me.f_max = max
        Me.f_timeDelayHelper = timeDelayHelper_
        End Sub
    

        Public Overridable Overloads Function getLikelyhoodIntegerArray() As Object()()
        Return Me.f_likelyhoodIntegerArray
        End Function
    

        Public Overridable Overloads Function getRepeatLikelyhoodIntegerArray() As Object()
        Return Me.f_repeatLikelyhoodIntegerArray
        End Function
    

        Public Overridable Overloads Function getMax() As Integer
        Return Me.f_max
        End Function
    

        Public Overridable Overloads Function getTimeDelayHelper() As TimeDelayHelper
        Return Me.f_timeDelayHelper
        End Function
    

        Public Overridable Overloads Function toHashtable() As ABHashtable
        Dim hashtable_ As ABHashtable = StdUtil.getInstance().createHashtable()
        hashtable_.put(InputProbability.f_INPUT_PROBABILITY, Me)
        Return hashtable_
        End Function
    End Class

End Namespace

