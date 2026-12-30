/*{ "ISFVSN": "2.0", "DESCRIPTION": "A supermassive black hole silhouette is framed by an intense Doppler-shifted accretion disk and glowing atmospheric corona.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 4.0 }, { "NAME": "uRadius", "TYPE": "float", "DEFAULT": 0.28, "MIN": 0.1, "MAX": 0.5 }, { "NAME": "uSwirl", "TYPE": "float", "DEFAULT": 1.8, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uCorona", "TYPE": "float", "DEFAULT": 7.5, "MIN": 2.0, "MAX": 20.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = TIME * uSpeed;
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float horizonMask = smoothstep(uRadius, uRadius + 0.02, r);
    float warpedTheta = theta + uSwirl / max(r, 0.05) - t;
    float disk = sin(warpedTheta * 6.0 + r * 15.0) * 0.5 + 0.5;
    disk *= exp(-abs(r - uRadius * 1.4) * 5.0);
    float corona = exp(-abs(r - uRadius) * uCorona) * (1.0 + audioBoost * 2.0);
    vec3 col = vec3(0.0);
    col += vec3(0.2, 0.7, 1.0) * disk * horizonMask;
    col += vec3(1.0, 0.8, 0.3) * corona * horizonMask;
    col *= horizonMask;
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
