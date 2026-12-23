/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Neon RGB chromatic data stream glitch",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "sliceDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 32.0 },
    { "NAME": "glitchIntensity", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "streamCount", "TYPE": "float", "DEFAULT": 24.0, "MIN": 8.0, "MAX": 48.0 },
    { "NAME": "chromaSpread", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.2 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 1.5 }
  ]
}*/
float hash11(float p) {
    return fract(sin(p * 127.1) * 43758.5453123);
}

float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

vec3 hueRotate(vec3 col, float h) {
    vec3 k = vec3(0.57735, 0.57735, 0.57735);
    float a = h * 6.2831853;
    float c = cos(a);
    return col * c + cross(k, col) * sin(a) + k * dot(k, col) * (1.0 - c);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float loopT = mod(TIME * speed, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(loopT), sin(loopT));
    
    float beatKick = pow(clamp(audioBass, 0.0, 1.0), 2.5);
    float sliceY = floor((uv.y + 1.0) * sliceDensity);
    float sliceRnd = hash11(sliceY + tCircle.x * 2.0);
    
    float sliceActive = step(0.65, sliceRnd);
    float xShift = (sliceRnd - 0.5) * glitchIntensity * sliceActive * (0.35 + beatKick * 0.5);
    
    vec2 uvMod = uv;
    uvMod.x += xShift;
    
    vec3 col = vec3(0.0);
    
    for (int ch = 0; ch < 3; ch++) {
        float chOffset = (float(ch) - 1.0) * chromaSpread * (1.0 + beatKick);
        vec2 p = uvMod;
        p.x += chOffset;
        
        float colIdx = floor((p.x + 1.5) * streamCount);
        float colSeed = hash11(colIdx * 19.3);
        float speedMult = 0.5 + colSeed * 1.5;
        float streamY = fract(p.y * 3.0 + tCircle.y * speedMult * 2.0 + colSeed);
        
        float charCell = fract(p.y * 24.0);
        float charMask = step(0.2, fract(sin(floor(p.y * 24.0) + colSeed * 53.0) * 431.1));
        float streamLine = exp(-streamY * 5.0) * charMask;
        
        float wire = smoothstep(0.02, 0.0, abs(fract(p.x * streamCount) - 0.5) * (1.0 / streamCount));
        float signal = streamLine * 1.5 + wire * 0.3;
        
        if (ch == 0) col.r += signal;
        if (ch == 1) col.g += signal * 0.8;
        if (ch == 2) col.b += signal * 1.2;
    }
    
    float centerCut = smoothstep(0.05, 0.25, length(uv));
    col *= centerCut * glowIntensity;
    
    float luma = max(col.r, max(col.g, col.b));
    col *= smoothstep(0.02, 0.08, luma);
    col = hueRotate(col, hueShift);
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
