/*{ "ISFVSN": "2.0", "DESCRIPTION": "Massive chamfered steel-and-concrete industrial gates flank a clear central shaft while an orbiting point light throws sharp specular glints across beveled architectural ribs.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.5, "MAX": 2.5 }, { "NAME": "glitchAmount", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 } ] }*/
vec3 acesApprox(vec3 x) { return clamp((x * (2.51 * x + 0.03)) / (x * (2.43 * x + 0.59) + 0.14), 0.0, 1.0); }
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv /= max(scale, 0.1);
    float t = mod(TIME * speed, 8.0) * 0.78539816;
    vec3 ro = vec3(0.0, 0.0, -3.0);
    vec3 rd = normalize(vec3(uv, 1.0));
    float d = 0.0, t_hit = 0.0;
    vec3 p = ro;
    for(int i=0; i<32; i++) {
        p = ro + rd * t_hit;
        p.xy = abs(p.xy) - vec2(0.8, 0.5);
        float box = max(p.x, p.y);
        d = box;
        t_hit += d * 0.7;
        if(d < 0.005 || t_hit > 10.0) break;
    }
    vec3 col = vec3(0.0);
    if(t_hit < 10.0 && length(uv) > 0.35) {
        vec3 lightPos = vec3(sin(t)*2.0, cos(t)*2.0, -1.0);
        vec3 lightDir = normalize(lightPos - p);
        float diff = max(dot(lightDir, vec3(0.0, 0.0, -1.0)), 0.0);
        col = vec3(0.15, 0.18, 0.22) + vec3(0.8, 0.2, 0.1) * diff * (1.0 + audioBass);
    }
    col = acesApprox(col);
    gl_FragColor = vec4(col, 1.0);
}
