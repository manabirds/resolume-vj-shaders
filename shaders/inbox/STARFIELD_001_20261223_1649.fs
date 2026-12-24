/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Radial comet trails warp overlay",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.0, "MAX": 5.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.3, "MAX": 2.5 },
    { "NAME": "uTrailLength", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.1, "MAX": 1.2 },
    { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.15, "MIN": 0.02, "MAX": 0.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }
  ]
}*/
float hash11(float p) {
    return fract(sin(p * 127.1) * 43758.5453123);
}

float hash21(vec2 p) {
    return fract(sin(dot(p, vec2(127.1, 311.7))) * 43758.5453123);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    
    float loopT = mod(TIME * uSpeed, 8.0) / 8.0;
    float kick = pow(clamp(uAudioLow + audioBass, 0.0, 1.0), 2.5);
    
    vec3 accumCol = vec3(0.0);
    
    for (int layer = 0; layer < 4; layer++) {
        float fl = float(layer);
        float sectors = floor((32.0 + fl * 16.0) * uDensity);
        float normTheta = (theta + 3.14159265) / 6.2831853;
        float secID = floor(normTheta * sectors);
        
        float rnd = hash21(vec2(secID, fl * 13.7));
        float zOffset = fract(loopT + rnd + kick * 0.15);
        
        float safeR = uSpread + rnd * 0.1;
        float headR = safeR + zOffset * (1.2 - safeR);
        float tailR = max(safeR, headR - uTrailLength * (0.3 + zOffset * 0.7));
        
        float secFract = fract(normTheta * sectors) - 0.5;
        float lateralDist = abs(secFract) * (6.2831853 / sectors) * r;
        
        if (r >= tailR && r <= headR) {
            float trailT = (r - tailR) / max(headR - tailR, 0.001);
            float coreGlow = exp(-lateralDist * 90.0) * pow(trailT, 2.0);
            
            vec3 starCol = mix(vec3(0.1, 0.6, 1.0), vec3(0.85, 0.95, 1.0), trailT);
            if (rnd > 0.7) starCol = mix(starCol, vec3(0.8, 0.3, 1.0), 0.6);
            
            accumCol += starCol * coreGlow * (1.5 + kick * 2.0);
        }
    }
    
    accumCol *= smoothstep(uSpread, uSpread + 0.1, r);
    
    float luma = max(accumCol.r, max(accumCol.g, accumCol.b));
    accumCol *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(accumCol.r, max(accumCol.g, accumCol.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(accumCol, alpha);
}
