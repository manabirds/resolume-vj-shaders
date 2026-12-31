/*{ "ISFVSN": "2.0", "DESCRIPTION": "A supermassive black hole event horizon bends background light into a luminous asymmetric accretion ring wrapped in fiery coronal plumes against deep space.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0) / 8.0 * 6.2831853;
    float audioMod = pow(clamp(audioLow, 0.0, 1.0), 2.5);
    theta += uSwirl / max(r, 0.05) - t;
    float disc = sin(theta * 5.0 + r * 10.0) * 0.5 + 0.5;
    float corona = exp(-abs(r - uRadius) * uCorona) * (disc + audioMod * 2.0);
    vec3 col = mix(vec3(1.0, 0.5, 0.1), vec3(1.0, 0.9, 0.6), disc) * corona;
    float horizon = smoothstep(uRadius, uRadius + 0.02, r);
    col *= horizon;
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = uAlphaMode ? clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0) : 1.0;
    gl_FragColor = vec4(col, alpha);
}
