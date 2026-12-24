/*{ "ISFVSN": "2.0", "DESCRIPTION": "Layer 4 Main Visual: Brutalist 3D monolithic metal gates", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "metalRefl", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.2, "MAX": 1.5 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    vec3 ro = vec3(cos(t)*1.5, sin(t*0.5)*0.5, -2.0 + TIME*0.5);
    vec3 rd = normalize(vec3(uv, 1.0));
    vec3 col = vec3(0.05);
    float d = 0.0;
    for(int i=0; i<32; i++) {
        vec3 p = ro + rd * d;
        vec3 q = mod(p + 2.0, 4.0) - 2.0;
        float box = length(max(abs(q) - vec3(0.8, 1.2, 0.4), 0.0)) - 0.1;
        if(box < 0.01 || d > 12.0) break;
        d += box * 0.5;
    }
    float fog = exp(-d * 0.15);
    vec3 wallColor = mix(vec3(0.1, 0.12, 0.15), vec3(0.8, 0.1, 0.1), pow(clamp(audioBass, 0.0, 1.0), 2.5));
    col = mix(vec3(0.02), wallColor * metalRefl, fog);
    gl_FragColor = vec4(col, 1.0);
}
