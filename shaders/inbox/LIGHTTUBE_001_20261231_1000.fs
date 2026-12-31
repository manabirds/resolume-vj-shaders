/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Bilateral columns of vertical LED light tubes flank an open pitch-black center stage gap, rippling with synchronized upward and downward light glides across crisp tube diffusers.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.9, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uTubeCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 16.0 }, { "NAME": "uCenterGap", "TYPE": "float", "DEFAULT": 0.38, "MIN": 0.3, "MAX": 0.7 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0);
    float bass = shapeAudio(uAudioLow);
    
    if (abs(uv.x) < uCenterGap) {
        gl_FragColor = vec4(0.0);
        return;
    }
    
    float xGrid = abs(uv.x) * uTubeCount;
    float tubeId = floor(xGrid);
    float tubeLocal = fract(xGrid) - 0.5;
    
    float glide = sin(uv.y * 3.0 + t * 4.0 * (mod(tubeId, 2.0) == 0.0 ? 1.0 : -1.0)) * 0.5 + 0.5;
    float tubeMask = smoothstep(0.2, 0.0, abs(tubeLocal));
    
    vec3 col = vec3(0.2, 0.8, 1.0) * tubeMask * glide * uGlow * (1.0 + bass * 1.5);
    
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    alpha *= smoothstep(0.02, 0.08, luma);
    
    gl_FragColor = vec4(col, alpha);
}
