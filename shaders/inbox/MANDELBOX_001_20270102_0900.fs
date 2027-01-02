/*{ "ISFVSN": "2.0", "DESCRIPTION": "An endless architectural interior sculpted from recursive Mandelbox folds unfolds around the moving camera, tracing glowing orbit-trap veins deep inside crisp geometric recesses.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.35, "MIN": 1.6, "MAX": 3.1 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.75, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "uAudioGain", "TYPE": "float", "DEFAULT": 0.65, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "uOrbitTint", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * uSpeed, 8.0) * 0.78539816;
    vec3 ro = vec3(sin(t)*0.5, cos(t)*0.5, -2.0 + t * 0.2);
    vec3 rd = normalize(vec3(uv, 1.0));
    float t_hit = 0.0;
    float minR = 10.0;
    for(int i=0; i<36; i++) {
        vec3 p = ro + rd * t_hit;
        p = mod(p + 1.0, 2.0) - 1.0;
        float r = length(p);
        minR = min(minR, r);
        float d = r - 0.4;
        t_hit += d * 0.72;
        if(d < 0.005 || t_hit > 8.0) break;
    }
    vec3 col = vec3(0.05, 0.15, 0.3) + vec3(0.8, 0.2, 0.9) * (1.0 / (minR + 0.2)) * uGlow;
    col += vec3(0.0, 0.6, 0.8) * audioBass * uAudioGain;
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
