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

    Public Class PCGameInputMapping
        Inherits PersistentInputMapping
    

        Public Sub New()
            MyBase.New(GamePersistanceStrings.getInstance().f_SAVED_INPUT_CONFIGURATION_RECORD_ID)
        
        End Sub
    

        Public Overloads Overrides Sub init(ByVal abeClientInformation As AbeClientInformationInterface)
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_INIT)
        PCKeyFactory.getInstance()
        TouchMotionGestureFactory.getInstance()
        TrackballMotionGestureFactory.getInstance()
        BasicTouchInputFactory.getInstance()
        MyBase.init(abeClientInformation)
        If (Me.getTotalMapped() = 0) OrElse Me.isDefaultNew() Then
            Me.getInputMapping().addMapping(Me.getDefault())
            Me.save(abeClientInformation)
        End If
        End Sub
    

        Public Overloads Overrides Function isDelete(ByVal input_ As Input) As Boolean
        If JR.same(input_, PCKeyFactory.getInstance().f_DEL) Then
            Return True
        Else
            Return False
        End If
        End Function
    

        Public Overloads Overrides Function isSystemInput(ByVal input_ As Input) As Boolean
        Return False
        End Function
    End Class

End Namespace

