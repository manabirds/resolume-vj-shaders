/*{ "ISFVSN": "2.0", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Topographic elevation contour lines with pseudo-3D perspective tilt.", "CATEGORIES": ["CONTOUR"], "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

float noise(vec2 p) {
    return sin(p.x * 3.14 + cos(p.y)) * cos(p.y * 3.14 + sin(p.x));
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.y += uTilt;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    
    vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.2;
    float h = noise(p) * 0.5 + noise(p * 2.0) * 0.25 + 0.5;
    
    float scaledH = h * uLevels;
    float d = abs(fract(scaledH) - 0.5);
    float aa = max(fwidth(scaledH), 1e-4);
    float contour = smoothstep(aa * 1.5, 0.0, d);
    
    float audioBoost = shapeAudio(uAudioMid);
    vec3 col = mix(vec3(0.0, 0.7, 0.9), vec3(1.0, 0.8, 0.2), h);
    col *= contour * (1.0 + audioBoost * 1.0);
    
    col = (1.0 - exp(-col * 1.3));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
