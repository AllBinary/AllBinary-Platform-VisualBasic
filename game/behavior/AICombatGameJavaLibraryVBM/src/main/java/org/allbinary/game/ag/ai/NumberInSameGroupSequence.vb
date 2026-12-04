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

    Public Class NumberInSameGroupSequence
        Public f_NUMBER_ON_SAME_TEAM_SEQUENCE_ZERO As Object
        Public f_NUMBER_ON_SAME_TEAM_SEQUENCE_ONE As Object
        Public f_NUMBER_ON_SAME_TEAM_SEQUENCE_TWO As Object
        Public f_NUMBER_ON_SAME_TEAM_SEQUENCE_THREE As Object
        Public f_NUMBER_ON_SAME_TEAM_SEQUENCE_FOUR As Object
        Public f_NUMBER_ON_SAME_TEAM_SEQUENCE_FIVE As Object
        Public f_NUMBER_ON_SAME_TEAM_SEQUENCE_SIX As Object
        Public f_NUMBER_ON_SAME_TEAM_SEQUENCE_SEVEN As Object
        Public f_NUMBER_ON_SAME_TEAM_SEQUENCE_EIGHT As Object
        Public f_NUMBER_ON_SAME_TEAM_SEQUENCE_NINE As Object
        Public f_NUMBER_ON_SAME_TEAM_SEQUENCE As Object()
    

        Public Shared Overloads Function getInstance() As NumberInSameGroupSequence
        Return New NumberInSameGroupSequence()
        End Function
    

        Public Sub New()
        Dim smallIntegerSingletonFactory_ As SmallIntegerSingletonFactory = SmallIntegerSingletonFactory.getInstance()
        Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_ZERO = smallIntegerSingletonFactory_.getAt(100)
        Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_ONE = smallIntegerSingletonFactory_.getAt(101)
        Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_TWO = smallIntegerSingletonFactory_.getAt(102)
        Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_THREE = smallIntegerSingletonFactory_.getAt(103)
        Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_FOUR = smallIntegerSingletonFactory_.getAt(104)
        Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_FIVE = smallIntegerSingletonFactory_.getAt(105)
        Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_SIX = smallIntegerSingletonFactory_.getAt(106)
        Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_SEVEN = smallIntegerSingletonFactory_.getAt(107)
        Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_EIGHT = smallIntegerSingletonFactory_.getAt(108)
        Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_NINE = smallIntegerSingletonFactory_.getAt(109)
        Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE = New Object() {Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_ZERO, Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_ONE, Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_THREE, Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_FOUR, Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_FIVE, Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_SIX, Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_SEVEN, Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_EIGHT, Me.f_NUMBER_ON_SAME_TEAM_SEQUENCE_NINE}
        End Sub
    End Class

End Namespace

