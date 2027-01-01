/*{
  "ISFVSN": "2.0",
  "TYPE": "generator",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Jagged energy blast rings decelerate outward with split wavelength radii, scattering fleeting radial chromatic needles across the black perimeter before snapping sharply back.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.0, "MAX": 4.0 },
    { "NAME": "uWaves", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 4.0 },
    { "NAME": "uDispersion", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.0, "MAX": 0.08 },
    { "NAME": "uJaggedness", "TYPE": "float", "DEFAULT": 0.06, "MIN": 0.0, "MAX": 0.18 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float loopT = mod(TIME * uSpeed * 0.25, 1.0);
    float audioB = shapeAudio(uAudioLow) * 0.45;
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 4; i++) {
        if (float(i) >= uWaves) continue;
        float phaseOffset = float(i) * 0.25;
        float pTime = mod(loopT + phaseOffset, 1.0);
        
        // Ballistic deceleration expansion curve: sqrt/pow shaped
        float waveR = pow(pTime, 0.55) * 1.15 + audioB;
        
        // Angular ridged noise for spikes
        float spikeNoise = abs(sin(theta * 12.0 + float(i) * 2.1 + TIME)) * 0.5 +
                           abs(sin(theta * 24.0 - TIME * 2.0)) * 0.3 +
                           abs(sin(theta * 48.0 + float(i))) * 0.2;
        float jaggedR = waveR + (spikeNoise - 0.5) * uJaggedness * (1.0 - pTime);
        
        // Spectral dispersion offsets
        float distR = abs(r - (jaggedR - uDispersion));
        float distG = abs(r - jaggedR);
        float distB = abs(r - (jaggedR + uDispersion));
        
        float ringWidth = 0.012 + 0.015 * (1.0 - pTime);
        float lifeFade = sin(pTime * 3.14159265);
        
        float cr = exp(-distR * distR / (ringWidth * ringWidth * 0.5));
        float cg = exp(-distG * distG / (ringWidth * ringWidth * 0.5));
        float cb = exp(-distB * distB / (ringWidth * ringWidth * 0.5));
        
        // White hot blast crest
        float coreWhite = min(min(cr, cg), cb) * 0.8;
        
        vec3 waveCol = vec3(cr * 1.2, cg * 0.85, cb * 1.4) * lifeFade;
        waveCol += vec3(coreWhite) * lifeFade * (1.0 + audioB * 2.0);
        
        col += waveCol;
    }
    
    // Tone mapping and black floor cut
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
