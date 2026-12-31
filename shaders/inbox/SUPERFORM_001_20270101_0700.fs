/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] A luminous multi-lobed Gielis superformula emblem continuously morphs its petal count and sharpness while radiating concentric glowing contour echoes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 9.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    float audioSum = pow(clamp(uAudioLow + uAudioMid, 0.0, 1.0), 2.5);
    
    float r = length(uv) * uScale;
    float theta = atan(uv.y, uv.x);
    
    float m = uLobes + floor(uMorph * 2.0 * sin(t * 0.5));
    float a = 1.0, b = 1.0;
    float n1 = 0.3, n2 = 1.7, n3 = 1.7;
    float part1 = pow(abs(cos(m * theta * 0.25) / a), n2);
    float part2 = pow(abs(sin(m * theta * 0.25) / b), n3);
    float radFunc = pow(part1 + part2, -1.0 / n1) + audioSum * 0.2;
    
    float d = abs(r - radFunc);
    float ring = fract(d * uLayers - t);
    float line = smoothstep(0.08, 0.0, abs(ring - 0.5));
    
    vec3 col = vec3(0.0, 0.7, 1.0) * line * uGlow;
    col += vec3(0.6, 0.2, 1.0) * smoothstep(0.2, 0.0, d);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
