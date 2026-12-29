/*{ "ISFVSN": "2.0", "DESCRIPTION": "Symmetric arrays of articulated stage lighting bars tilt and pulse bright warm energy across edges. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.1, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uBarCount", "TYPE": "float", "DEFAULT": 8.0, "MIN": 4.0, "MAX": 12.0 }, { "NAME": "uSpread", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.3, "MAX": 1.4 }, { "NAME": "uStrobe", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioHigh", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(uAudioHigh, 0.0, 1.0), 2.5);
    vec2 p = vec2(abs(uv.x), uv.y);
    vec3 col = vec3(0.0);
    for(int i=0; i<12; i++) {
        if (float(i) < uBarCount) {
            float yPos = (float(i) - 5.5) * 0.08 * uSpread;
            float barDist = abs(p.y - yPos);
            float intensity = 0.005 / (barDist + 0.001);
            col += vec3(1.0, 0.7, 0.2) * intensity * (1.0 + audioMod * 2.0);
        }
    }
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
