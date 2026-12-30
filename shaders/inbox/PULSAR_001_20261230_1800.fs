/*{ "ISFVSN": "2.0", "DESCRIPTION": "Concentric shockwave rings and symmetric rotating radio beams erupt from a brilliant central star core set against deep pitch black.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.4, "MIN": 0.0, "MAX": 5.0 }, { "NAME": "uRingFreq", "TYPE": "float", "DEFAULT": 18.0, "MIN": 4.0, "MAX": 40.0 }, { "NAME": "uBeamCount", "TYPE": "float", "DEFAULT": 1.0, "MIN": 1.0, "MAX": 4.0 }, { "NAME": "uBeamTightness", "TYPE": "float", "DEFAULT": 40.0, "MIN": 10.0, "MAX": 120.0 }, { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "uAlphaMode", "TYPE": "bool", "DEFAULT": true } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float r = length(uv);
    float theta = atan(uv.y, uv.x);
    float t = mod(TIME * uSpeed, 8.0);
    float audioBoost = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    float ringArg = r * uRingFreq - t * 4.0;
    float s = sin(ringArg);
    float rings = pow(max(s, 0.0), 8.0) * exp(-r * 1.5);
    float rot = t * 0.5;
    float beam = pow(abs(cos((theta - rot) * uBeamCount)), uBeamTightness) * smoothstep(1.2, 0.1, r);
    float core = 0.05 / (r + 0.02 + audioBoost * 0.05);
    vec3 col = vec3(0.0);
    col += vec3(0.1, 0.7, 1.0) * rings * (1.0 + audioBoost * 2.0);
    col += vec3(0.6, 0.9, 1.0) * beam * (1.0 + audioBoost);
    col += vec3(0.9, 0.95, 1.0) * core;
    col = col / (1.0 + col);
    float luma = dot(col, vec3(0.2126, 0.7152, 0.0722));
    col *= smoothstep(0.02, 0.08, luma);
    float alpha = 1.0;
    if (uAlphaMode) {
        alpha = clamp(max(col.r, max(col.g, col.b)), 0.0, 1.0);
    }
    gl_FragColor = vec4(col, alpha);
}
