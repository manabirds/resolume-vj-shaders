/*{ "ISFVSN": "2.0", "TYPE": "SOURCE", "DESCRIPTION": "A forward-racing camera threads an unobstructed cylindrical flight corridor past cantilevered brutalist steel arches and mechanical turbine ribs grazed by an orbiting spotlight.", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    vec3 ro = vec3(0.0, 0.0, t * 2.0);
    vec3 rd = normalize(vec3(uv, 1.0));
    float d = 0.0;
    float rLen = 0.0;
    for (int i = 0; i < 32; i++) {
        vec3 p = ro + rd * rLen;
        float r = length(p.xy);
        if (r < 1.0) {
            rLen += 0.1;
            continue;
        }
        float wall = 2.5 - r + 0.2 * sin(p.z * 2.0 + t);
        rLen += max(wall * 0.5, 0.05);
    }
    vec3 col = vec3(0.05, 0.07, 0.1) * (1.0 - rLen * 0.05);
    col += vec3(1.0, 0.2, 0.1) * max(0.0, 1.0 - rLen * 0.1);
    gl_FragColor = vec4(col, 1.0);
}
