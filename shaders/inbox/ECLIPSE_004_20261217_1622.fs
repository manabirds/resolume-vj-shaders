/*{
  "ISFVSN": "2.0",
  "TYPE": "FF_SOURCE",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 },
    { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = (mod(TIME * uSpeed, 8.0) / 8.0) * 6.2831853;
    float audio = pow(clamp(max(uAudioLow, audioBass), 0.0, 1.0), 2.5);
    
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float currentRadius = uRadius + audio * 0.05;
    float eventHorizon = smoothstep(currentRadius - 0.005, currentRadius + 0.02, r);
    
    float twistedTheta = theta + uSwirl / max(r, 0.05) - t;
    vec2 noiseUV = vec2(cos(twistedTheta), sin(twistedTheta)) * 2.0 + vec2(r * 3.0);
    float plasma = sin(noiseUV.x * 4.0 + sin(noiseUV.y * 3.0)) * 0.5 + 0.5;
    
    float corona = exp(-abs(r - currentRadius) * uCorona);
    vec3 baseCol = 0.5 + 0.5 * cos(vec3(0.0, 1.5, 3.0) + plasma * 3.0 + hueShift * 6.28);
    
    vec3 col = baseCol * corona * (1.5 + plasma * 1.0) * eventHorizon;
    
    float luma = max(col.r, max(col.g, col.b));
    float blackCut = smoothstep(0.02, 0.08, luma);
    col *= blackCut;
    
    float alpha = uAlphaMode ? clamp(luma * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
