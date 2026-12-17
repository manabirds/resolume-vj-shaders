/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Black hole eclipse accretion disk and corona overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float t = mod(TIME * uSpeed, 8.0) * (6.2831853 / 8.0);
    vec2 tRot = vec2(cos(t), sin(t));
    float kick = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    
    float swirlAngle = theta + uSwirl / max(r, 0.05) - tRot.x * 2.0;
    float filaments = sin(swirlAngle * 6.0 + sin(r * 20.0)) * 0.5 + 0.5;
    filaments *= sin(swirlAngle * 12.0 - r * 30.0) * 0.5 + 0.5;
    
    float coronaFalloff = exp(-abs(r - uRadius) * (uCorona - kick * 2.5));
    float holeMask = smoothstep(uRadius, uRadius + 0.02, r);
    
    vec3 colCyan = vec3(0.0, 0.8, 1.0);
    vec3 colGold = vec3(1.0, 0.7, 0.2);
    vec3 colCore = vec3(1.0, 0.95, 0.9);
    
    vec3 diskCol = mix(colGold, colCyan, sin(swirlAngle + t) * 0.5 + 0.5);
    diskCol = mix(diskCol, colCore, filaments * 0.7);
    
    vec3 col = diskCol * coronaFalloff * (0.8 + filaments * 1.2) * holeMask;
    col += colCyan * exp(-r * 3.0) * kick * 0.4 * holeMask;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (col + vec3(1.0));
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
