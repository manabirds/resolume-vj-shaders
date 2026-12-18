/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "DESCRIPTION": "High-Contrast Moire Interference",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 28.0, "MIN": 5.0, "MAX": 80.0 },
    { "NAME": "uOffset", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uSharpness", "TYPE": "float", "DEFAULT": 12.0, "MIN": 2.0, "MAX": 30.0 },
    { "NAME": "uAudioFFT", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 center1 = vec2(-uOffset, 0.0) + tCircle * 0.1;
    vec2 center2 = vec2(uOffset, 0.0) - tCircle * 0.1;
    
    float d1 = length(uv - center1);
    float wave1 = sin(d1 * uDensity - t * 2.0);
    
    float rotAngle = tCircle.x * 1.5;
    mat2 rot = mat2(cos(rotAngle), sin(rotAngle), -sin(rotAngle), cos(rotAngle));
    vec2 rotUV = rot * (uv - center2);
    float wave2 = cos(rotUV.x * uDensity + t * 2.0);
    
    float interference = wave1 * wave2;
    float laserPattern = exp(-abs(interference) * (uSharpness * 0.3));
    
    float audioBoost = pow(clamp(uAudioFFT + audioBass, 0.0, 1.0), 2.5) * 2.0;
    laserPattern *= (1.0 + audioBoost);
    
    vec3 colorScheme = 0.5 + 0.5 * cos(hueShift * 6.283 + vec3(0.0, 2.0, 4.0) + interference * 2.0);
    vec3 col = laserPattern * colorScheme;
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
