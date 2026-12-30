/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An intricate symmetrical emblem shifts smoothly through exotic geometric states via the Gielis superformula, casting fine vector rims into surrounding obsidian silence.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.2, "MAX": 2.0 }, { "NAME": "uLobes", "TYPE": "float", "DEFAULT": 5.0, "MIN": 2.0, "MAX": 10.0 }, { "NAME": "uMorph", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.1, "MAX": 3.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0);
    
    float r = length(uv) * uScale;
    float theta = atan(uv.y, uv.x);
    
    float a = 1.0, b = 1.0;
    float m = uLobes + sin(t * 0.5) * 1.5;
    float n1 = 0.3, n2 = 1.7, n3 = 1.7;
    float rad = pow(pow(abs(cos(m * theta / 4.0) / a), n2) + pow(abs(sin(m * theta / 4.0) / b), n3), -1.0 / n1);
    
    float ring = abs(sin((r - rad + t * 0.5) * uLayers * 3.14159));
    ring = smoothstep(0.15, 0.0, ring) * (1.0 + shapeAudio(uAudioLow) * 2.0);
    
    vec3 col = vec3(0.1, 0.8, 1.0) * ring * uGlow;
    col += vec3(0.9, 0.2, 0.9) * ring * 0.5;
    col = acesApprox(col);
    
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(smoothstep(0.02, 0.08, luma) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
