/*{ "ISFVSN": "2.0", "DESCRIPTION": "Tilted brass navigation rings intersect at precise angles around an immaculate central void. [Layer3 / Blend: Add or Screen]", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.4, "MIN": 0.0, "MAX": 2.5 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uTicks", "TYPE": "float", "DEFAULT": 72.0, "MIN": 24.0, "MAX": 144.0 }, { "NAME": "uTilt", "TYPE": "float", "DEFAULT": 0.45, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAudioMid", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(uAudioMid, 0.0, 1.0), 2.5);
    float r = length(uv);
    vec3 col = vec3(0.0);
    for(int i=0; i<4; i++) {
        float angle = t * (float(i) + 1.0) * 0.5;
        vec2 p = vec2(uv.x * cos(angle) - uv.y * sin(angle), uv.x * sin(angle) + uv.y * cos(angle));
        p.y /= (0.3 + uTilt);
        float ringDist = abs(length(p) - 0.4 * float(i+1));
        col += vec3(1.0, 0.8, 0.3) * (0.005 / (ringDist + 0.001)) * (1.0 + audioMod);
    }
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
