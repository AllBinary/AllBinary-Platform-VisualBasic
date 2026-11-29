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

    Public Class NoThirdPartyStore
        Inherits ThirdPartyStore
    

        Public Sub New()
            MyBase.New(StringUtil.getInstance().f_EMPTY_STRING)
        
        End Sub
    

        Public Overloads Overrides Sub authorize(ByVal clientInformationInterface As AbeClientInformationInterface)
        Me.setAuthorized(True)
        End Sub
    End Class

End Namespace

