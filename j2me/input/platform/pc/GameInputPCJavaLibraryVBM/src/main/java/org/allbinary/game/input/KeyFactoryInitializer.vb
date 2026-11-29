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

    Public Class KeyFactoryInitializer
        Inherits Init
        Public f_logUtil As LogUtil

        Public Sub New()
            Me.jfields_KeyFactoryInitializer()
        End Sub

        Private Sub jfields_KeyFactoryInitializer()
            Me.f_logUtil = LogUtil.getInstance()
        End Sub
    

        Public Overloads Overrides Sub init()
        Me.f_logUtil.putF(Me.f_commonStrings.f_START, Me, Me.f_commonStrings.f_INIT)
        SmallIntegerSingletonFactory.getInstance().initWithRange(&H2D0, 6)
        End Sub
    End Class

End Namespace

