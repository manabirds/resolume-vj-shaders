/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Razor-sharp topographic elevation contour lines map out an ever-shifting procedural terrain across deep blackness.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uLevels", "TYPE": "float", "DEFAULT": 16.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.5, "MAX": 6.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 0.8 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
float shapeAudio(float a) {
    return pow(clamp(a, 0.0, 1.0), 2.5);
}

float noise(vec2 p) {
    return sin(p.x * 2.0) * cos(p.y * 2.0) * 0.5 + 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv.y += uTilt;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float mid = shapeAudio(audioMid + uAudioMid);
    
    vec2 p = uv * uScale + vec2(cos(t), sin(t)) * 0.2;
    float h = noise(p) + noise(p * 2.0) * 0.5;
    
    float f = h * uLevels;
    float contour = abs(fract(f) - 0.5) / max(fwidth(f), 0.0001);
    float line = smoothstep(0.1, 0.0, contour);
    
    vec3 col = mix(vec3(0.0, 0.7, 1.0), vec3(1.0, 0.8, 0.1), h) * line * (1.0 + mid);
    
    col = col / (1.0 + col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? smoothstep(0.02, 0.08, lum) : 1.0;
    
    gl_FragColor = vec4(col, alpha);
}
