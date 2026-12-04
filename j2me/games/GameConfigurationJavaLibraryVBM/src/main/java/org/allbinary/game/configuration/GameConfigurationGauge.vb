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

    Public Class GameConfigurationGauge
        Inherits Gauge
    

        Public Sub New(ByVal gameConfiguration_ As GameConfiguration)
            MyBase.New(gameConfiguration_.getName(), gameConfiguration_.isModifiable().booleanValue(), gameConfiguration_.getMaxValue().intValue() - gameConfiguration_.getMinValue().intValue(), gameConfiguration_.getValue().intValue() - gameConfiguration_.getMinValue().intValue())
        
        End Sub
    End Class

End Namespace

