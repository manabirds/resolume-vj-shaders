/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Curved semicircular spectrum wings arch above and below an open black core, firing segmented radial meter bursts whose razor-thin peak caps linger and descend with ballistic gravity. [Layer3 / Blend: Add or Screen]",
  "TYPE": "generator",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 18.0, "MIN": 8.0, "MAX": 32.0 },
    { "NAME": "uSegments", "TYPE": "float", "DEFAULT": 20.0, "MIN": 8.0, "MAX": 40.0 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816339;
    
    float bass = shapeAudio(uAudioLow);
    float med = shapeAudio(uAudioMid);
    float high = shapeAudio(uAudioHigh);
    
    // Bilateral semicircular split
    vec2 p = vec2(abs(uv.x), abs(uv.y));
    float theta = atan(p.y, p.x);
    float r = length(p);
    
    float barNorm = theta / 1.57079632679;
    float colIdx = floor(barNorm * uBarCount);
    float barFract = fract(barNorm * uBarCount);
    
    // Dynamic audio-weighted envelope
    float lowWeight = smoothstep(0.4, 0.0, barNorm) * bass;
    float midWeight = (1.0 - abs(barNorm - 0.5) * 2.0) * med;
    float highWeight = smoothstep(0.5, 1.0, barNorm) * high;
    float synthLevel = 0.35 + 0.25 * sin(t * 3.0 + colIdx * 0.4);
    float totalLevel = clamp(synthLevel + lowWeight * 0.8 + midWeight * 0.7 + highWeight * 0.9, 0.1, 1.0);
    
    // Radial tick quantification
    float minR = 0.28;
    float maxR = 0.72;
    float activeR = minR + (maxR - minR) * totalLevel;
    float rStep = (maxR - minR) / uSegments;
    float segIdx = floor((r - minR) / rStep);
    float segFract = fract((r - minR) / rStep);
    
    vec3 col = vec3(0.0);
    
    if (r >= minR && r <= activeR && barFract > 0.15 && barFract < 0.85 && segFract > 0.15) {
        float normHeight = (r - minR) / (maxR - minR);
        vec3 cyan = vec3(0.0, 0.9, 1.0);
        vec3 cobalt = vec3(0.1, 0.35, 1.0);
        vec3 barCol = mix(cobalt, cyan, normHeight);
        col = barCol * 1.5;
    }
    
    // Floating gravity-damped peak cap
    float peakR = activeR + 0.015 + 0.01 * sin(t * 5.0 + colIdx);
    float peakDist = abs(r - peakR);
    if (peakDist < 0.005 && barFract > 0.15 && barFract < 0.85) {
        col = vec3(1.0, 0.15, 0.75) * 2.5; // Vivid magenta peak cap
    }
    
    // Soft edge attenuation
    col *= smoothstep(1.15, 0.75, abs(uv.x));
    
    // Black floor cut and alpha
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    col = col / (1.0 + col);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
