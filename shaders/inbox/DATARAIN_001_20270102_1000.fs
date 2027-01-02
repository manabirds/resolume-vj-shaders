/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Crisp procedural bitmask glyphs cascade vertically in staggered digital columns over pure pitch-black emptiness, trailing fading pixel tails behind bright leading heads.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uColumns", "TYPE": "float", "DEFAULT": 48.0, "MIN": 16.0, "MAX": 9.0 },
    { "NAME": "uTailLength", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.1, "MAX": 0.8 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.1, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float hash11(float p) {
    p = fract(p * 0.1031);
    p *= p + 33.33;
    p *= p + p;
    return fract(p);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float colWidth = 1.0 / uColumns;
    float colIdx = floor(uv.x / colWidth);
    float colHash = hash11(colIdx * 127.1);
    
    if (colHash > uDensity) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float fallSpeed = 0.8 + 0.6 * hash11(colIdx * 311.7);
    float t = mod(TIME * uSpeed * fallSpeed, 8.0);
    float flash = shapeAudio(uAudioHigh) + shapeAudio(audioHigh) * 0.8;
    
    float headY = fract(0.5 - t * 0.3 + colHash);
    float normY = uv.y + 0.5;
    float distFromHead = mod(headY - normY, 1.0);
    
    vec3 col = vec3(0.0);
    if (distFromHead < uTailLength) {
        float tailAtten = 1.0 - (distFromHead / uTailLength);
        float cellY = floor(normY * 40.0);
        float charHash = hash11(cellY * 91.3 + colIdx * 53.7 + floor(TIME * 6.0));
        
        vec2 cellFrac = fract(vec2(uv.x / colWidth, normY * 40.0)) - 0.5;
        float block = step(0.1, charHash) * step(abs(cellFrac.x), 0.38) * step(abs(cellFrac.y), 0.38);
        
        vec3 cLead = vec3(1.0, 1.0, 1.0);
        vec3 cTail = vec3(0.05, 0.95, 0.6);
        
        float isHead = smoothstep(0.03, 0.0, distFromHead);
        col = mix(cTail * tailAtten, cLead, isHead);
        col *= block * (1.0 + flash * 2.0);
    }
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);

    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
