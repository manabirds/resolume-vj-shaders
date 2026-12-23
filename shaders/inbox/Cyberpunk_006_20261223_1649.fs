/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "[Layer3 / Blend: Add or Screen] EDM Festival high-speed 3D perspective neon tunnel of glowing gates.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.02, "MIN": 0.005, "MAX": 0.05 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    vec3 col = vec3(0.0);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    for(int i = 0; i < 8; i++) {
        float fi = float(i);
        float z = mod(fi * 0.375 - t * 0.5, 3.0);
        vec2 scaledUV = uv / (z + 0.1);
        float box = max(abs(scaledUV.x), abs(scaledUV.y));
        float gate = abs(box - 0.5);
        float intensity = uGlow / (gate + 0.002) / (z + 0.5);
        vec3 gateCol = mix(vec3(0.0, 1.0, 1.0), vec3(1.0, 0.0, 0.7), fi / 7.0);
        col += gateCol * intensity * (1.0 + audioMod);
    }
    col = col / (col + vec3(1.0));
    float luma = dot(col, vec3(0.299, 0.587, 0.114));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
