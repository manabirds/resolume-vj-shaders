/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An architectural rig of stage blinder strobe light bars flashes with high-intensity warm white and amber pulses.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uBarAngle", "TYPE": "float", "DEFAULT": 0.785, "MIN": 0.0, "MAX": 1.57 }, { "NAME": "uDotDensity", "TYPE": "float", "DEFAULT": 12.0, "MIN": 4.0, "MAX": 24.0 }, { "NAME": "uStrobeDuty", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.45 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.3, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float layer3Alpha(vec3 col, float floorLow, float floorHigh) { float lum = dot(col, vec3(0.2126, 0.7152, 0.0722)); return smoothstep(floorLow, floorHigh, lum); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    uv.x = abs(uv.x);
    
    float loopProgress = mod(TIME * uSpeed, 8.0) / 8.0;
    float t = loopProgress * 6.2831853;
    
    vec3 col = vec3(0.0);
    
    for (int i = 0; i < 8; i++) {
        float fi = float(i) - 4.0;
        float c = cos(uBarAngle), s = sin(uBarAngle);
        vec2 barP = mat2(c, -s, s, c) * (uv - vec2(fi * 0.1, 0.0));
        
        if (abs(barP.x) < 0.02 && abs(barP.y) < 0.4) {
            float dotId = floor((barP.y + 0.4) * uDotDensity);
            float dotHash = fract(sin(dotId * 45.12 + fi) * 43758.5453);
            
            float flash = step(1.0 - uStrobeDuty, fract(t * 2.0 + dotHash));
            flash += shapeAudio(uAudioHigh);
            
            col += vec3(1.0, 0.9, 0.8) * flash * smoothstep(0.02, 0.005, abs(barP.x)) * uGlow;
        }
    }
    
    col = (1.0 - exp(-col * 1.3));
    col = acesApprox(col);
    float luma = max(col.r, max(col.g, col.b));
    float alpha = uAlphaMode > 0.5 ? layer3Alpha(col, 0.02, 0.08) : 1.0;
    alpha *= clamp(luma * 1.3, 0.0, 1.0);
    
    gl_FragColor = vec4(col, alpha);
}
