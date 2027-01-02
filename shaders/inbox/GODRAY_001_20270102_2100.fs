/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "Volumetric crepuscular god rays slice downward through billowing atmospheric smoke haze, casting stark luminous shafts across the expansive spatial canvas.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uRayDensity", "TYPE": "float", "DEFAULT": 10.0, "MIN": 3.0, "MAX": 24.0 },
    { "NAME": "uAngle", "TYPE": "float", "DEFAULT": -0.4, "MIN": -1.0, "MAX": 1.0 },
    { "NAME": "uHaze", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.8 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * uSpeed + phase * 6.2831853;
    float aLow = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    // Rotate coordinates for angle
    float c = cos(uAngle), s = sin(uAngle);
    vec2 rotUV = vec2(uv.x * c - uv.y * s, uv.x * s + uv.y * c);
    
    float ray = sin(rotUV.x * uRayDensity + rotUV.y * 3.0 + t);
    ray += sin(rotUV.x * (uRayDensity * 0.5) - t * 1.5);
    ray = clamp(ray * 0.5 + 0.5, 0.0, 1.0);
    
    float verticalFalloff = 1.0 - (uv.y + 0.5);
    float hazeNoise = 0.5 + 0.5 * sin(uv.x * 5.0 - uv.y * 4.0 + t * 0.5);
    
    vec3 col = mix(vec3(0.05, 0.1, 0.25), vec3(0.0, 0.6, 0.9), ray * verticalFalloff);
    col += vec3(1.0, 0.9, 0.7) * pow(ray, 3.0) * (0.5 + aLow * 1.0) * verticalFalloff;
    col *= uHaze * hazeNoise;
    
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}
