/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Glowing polar rose-curve lotus mandala [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 },
    { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 },
    { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float cycle = loopProgress * 6.2831853;
    float kick = shapeAudio(uAudioLow) * 0.2;
    
    vec3 colAcc = vec3(0.0);
    
    // Constant 5-layer loop
    for (int i = 0; i < 5; i++) {
        if (float(i) >= uLayers) continue;
        float fi = float(i);
        float dir = mod(fi, 2.0) == 0.0 ? 1.0 : -1.0;
        float layerRot = theta + dir * cycle * (0.3 + fi * 0.15);
        float layerRadius = (0.2 + fi * 0.12) * (1.0 + kick);
        
        float curveR = layerRadius * abs(cos((uPetals + fi) * layerRot * 0.5));
        float dist = abs(r - curveR);
        float beam = (uGlow * 1.5) / (dist + 0.008);
        
        vec3 layerColor = 0.5 + 0.5 * cos(vec3(0.0, 2.0, 4.0) + fi * 1.3 + cycle);
        colAcc += layerColor * beam;
    }
    
    // Central core
    colAcc += vec3(1.0, 0.95, 0.8) * (0.004 / (r + 0.015));
    
    float luma = dot(colAcc, vec3(0.299, 0.587, 0.114));
    colAcc *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(colAcc.r, max(colAcc.g, colAcc.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(colAcc, alpha);
}
