/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] An intricate multi-petaled polar rose curve blooms outward into a glowing luminous lotus mandala, casting soft neon highlights across symmetrical lobes.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed * 0.5, 8.0);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5) * 0.2;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    vec3 col = vec3(0.0);
    for(int i = 0; i < 5; i++) {
        if(float(i) >= uLayers) continue;
        float phaseOffset = float(i) * 0.3 + t;
        float roseRadius = 0.35 + 0.15 * cos(phaseOffset) + audioBoost;
        float curve = abs(r - roseRadius * abs(cos(uPetals * theta + phaseOffset * 0.5)));
        float line = uGlow / (curve + 0.005);
        vec3 layerColor = vec3(sin(float(i) + 1.0), cos(float(i) + 2.0), 1.0) * 0.5 + 0.5;
        col += layerColor * line;
    }
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    float alpha = uAlphaMode ? clamp(luma * 1.5, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
