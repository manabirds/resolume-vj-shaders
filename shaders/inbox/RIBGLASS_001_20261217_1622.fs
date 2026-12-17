/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRibs", "TYPE": "float", "DEFAULT": 24.0, "MIN": 4.0, "MAX": 64.0 },
    { "NAME": "uRefraction", "TYPE": "float", "DEFAULT": 0.18, "MIN": 0.0, "MAX": 0.5 },
    { "NAME": "uIridescence", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 3.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
vec3 palette(in float t, in vec3 a, in vec3 b, in vec3 c, in vec3 d) {
    return a + b * cos(6.283185 * (c * t + d));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float ribUvX = uv.x * uRibs;
    float ribId = floor(ribUvX);
    float ribLocal = fract(ribUvX) - 0.5;
    
    float normalZ = sqrt(max(0.0, 0.25 - ribLocal * ribLocal));
    float lensNormalX = ribLocal / 0.5;
    
    float audioBoost = pow(clamp(max(uAudioMid, audioMed), 0.0, 1.0), 2.5) * 0.2;
    float refAmount = uRefraction + audioBoost;
    vec2 refrUV = uv + vec2(lensNormalX * refAmount, 0.0);
    
    vec2 liquidPos = refrUV * 2.5;
    float fluid = sin(liquidPos.y * 3.0 + tCircle.x * 2.0 + sin(liquidPos.x * 2.0 + tCircle.y));
    fluid += 0.5 * sin(liquidPos.x * 5.0 - tCircle.y * 3.0 + ribId * 0.1);
    
    vec3 col = palette(fluid * 0.3 + uIridescence * 0.2 + hueShift,
                       vec3(0.5, 0.5, 0.5),
                       vec3(0.5, 0.5, 0.5),
                       vec3(1.0, 1.0, 1.0),
                       vec3(0.0, 0.33, 0.67));
    
    float highlight = pow(clamp(normalZ, 0.0, 1.0), 8.0) * 0.4;
    float edgeShadow = smoothstep(0.48, 0.5, abs(ribLocal));
    col = (col + vec3(highlight)) * (1.0 - edgeShadow * 0.6);
    
    gl_FragColor = vec4(col, 1.0);
}
