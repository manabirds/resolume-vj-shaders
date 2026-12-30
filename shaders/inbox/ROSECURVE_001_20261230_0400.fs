/*{ "ISFVSN": "2.0", "DESCRIPTION": "An intricate 12-petaled lotus rose curve blooms softly around a pitch-black negative space core. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uPetals", "TYPE": "float", "DEFAULT": 6.0, "MIN": 2.0, "MAX": 12.0 }, { "NAME": "uLayers", "TYPE": "float", "DEFAULT": 4.0, "MIN": 2.0, "MAX": 5.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.008, "MIN": 0.002, "MAX": 0.025 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float radius = 0.38 + 0.08 * audioMod;
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    vec3 col = vec3(0.0);
    for(int i=0; i<5; i++) {
        if(float(i) < uLayers) {
            float signVal = (mod(float(i), 2.0) == 0.0) ? 1.0 : -1.0;
            float angleOffset = t * signVal * (float(i) + 1.0) * 0.3;
            float d = abs(r - radius * abs(cos(uPetals * (theta + angleOffset))));
            float intensity = uGlow / (d + 0.002);
            vec3 layerCol = vec3(0.1 + 0.4 * float(i), 0.8, 1.0 - 0.2 * float(i));
            col += layerCol * intensity * (1.0 + 1.5 * audioMod);
        }
    }
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
