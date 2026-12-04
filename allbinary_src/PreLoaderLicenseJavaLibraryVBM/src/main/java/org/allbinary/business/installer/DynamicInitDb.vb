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

    Public Class DynamicInitDb
        Inherits InitDb
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface)
        Me.setHelper(InitDbHelperFactory.getInstance(abeClientInformation))
        End Sub
    

        Public Sub New(ByVal abeClientInformation As AbeClientInformationInterface, ByVal databaseConnectionInfoInterface_ As DatabaseConnectionInfoInterface)
        Me.setHelper(InitDbHelperFactory.getInstance(abeClientInformation, databaseConnectionInfoInterface_))
        End Sub
    End Class

End Namespace

