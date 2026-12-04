' Generated Code Do Not Modify
Option Strict Off
Option Explicit On
Option Infer Off
Option Compare Binary

Imports Microsoft.VisualBasic

' 
' AllBinary Open License Version 1 
' Copyright (c) 2022 AllBinary 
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

    Public Class CustomMapGeneratorBaseFactory
        Public Shared f_instance As CustomMapGeneratorBaseFactory

        Shared Sub New()
            CustomMapGeneratorBaseFactory.f_instance = New CustomMapGeneratorBaseFactory()
        End Sub
    

        Public Shared Overloads Function getInstance() As CustomMapGeneratorBaseFactory
        Return CustomMapGeneratorBaseFactory.f_instance
        End Function
    

        Public Sub New()
        End Sub
    

        Public Overridable Overloads Function create(ByVal raceTrackGeographicMap_ As RaceTrackGeographicMap) As CustomMapGeneratorBase
        Return New CustomMapGeneratorBase()
        End Function
    End Class

End Namespace

