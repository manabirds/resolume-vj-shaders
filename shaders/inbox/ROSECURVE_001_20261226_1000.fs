/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] Glowing polar rose-curve lotus mandala unfurls intricate trigonometric petal layers in wide negative space over a pure pitch-black backdrop.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.01, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.8, 1.0] } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
float shapeAudio(float a) { return pow(clamp(a, 0.0, 1.0), 2.5); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float low = shapeAudio(audioBass);
    vec3 col = vec3(0.0);
    for(int i = 0; i < 5; i++) {
        if(float(i) >= uLayers) continue;
        float scaleFactor = 0.3 + float(i) * 0.15;
        float rose = abs(r - scaleFactor * abs(cos(uPetals * theta + t * (float(i) + 1.0))));
        float line = smoothstep(uGlow * 1.5, uGlow, rose);
        col += primaryColor.rgb * line * (0.5 + 0.5 * float(i)) * (1.0 + low);
    }
    col = acesApprox(col);
    float lum = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * smoothstep(0.02, 0.08, lum), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
