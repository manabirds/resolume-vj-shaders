/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A symmetric fan of intense colored laser beams emanates upward from the bottom screen edge while leaving the central region pitch black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uEmitterCount", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 8.0 }, { "NAME": "uFanSpread", "TYPE": "float", "DEFAULT": 0.85, "MIN": 0.2, "MAX": 1.5 }, { "NAME": "uBeamDensity", "TYPE": "float", "DEFAULT": 7.0, "MIN": 3.0, "MAX": 14.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    float t = mod(TIME * uSpeed * 0.5, 8.0) * 0.785398;
    float highFactor = shapeAudio(audioHigh) * 1.5;
    
    if (uv.y > -0.45) {
        vec2 p = uv;
        p.y += 0.48;
        float r = length(p);
        float theta = atan(p.x, p.y);
        
        for (int i = 0; i < 4; i++) {
            if (float(i) * 2.0 >= uEmitterCount) break;
            float side = (float(i) - 1.5) * 0.35;
            vec2 ep = p - vec2(side, 0.0);
            float eTheta = atan(ep.x, ep.y);
            float eDist = length(ep);
            
            float beamPattern = sin(eTheta * uBeamDensity + t + float(i));
            beamPattern = pow(clamp(beamPattern, 0.0, 1.0), 8.0);
            
            float spreadMask = smoothstep(uFanSpread, 0.0, abs(eTheta));
            float falloff = 1.0 / (1.0 + eDist * eDist * 4.0);
            
            float intensity = beamPattern * spreadMask * falloff * (1.0 + highFactor);
            vec3 beamCol = mix(vec3(0.0, 0.9, 1.0), vec3(0.0, 1.0, 0.4), float(i) / 4.0);
            beamCol += vec3(1.0) * step(0.85, beamPattern);
            
            col += beamCol * intensity * 1.2;
        }
    }
    
    col = acesApprox(col);
    float luma = dot(col, vec2(0.299, 0.587));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
