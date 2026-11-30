/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "gridScale", "TYPE": "float", "DEFAULT": 5.0, "MIN": 1.0, "MAX": 20.0 }, { "NAME": "depth", "TYPE": "float", "DEFAULT": 2.0, "MIN": 0.5, "MAX": 5.0 }, { "NAME": "glowIntensity", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "accentColor", "TYPE": "color", "DEFAULT": [ 0.1, 0.8, 0.9, 1.0 ] } ] }*/

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = TIME * speed * 0.2;
    vec3 ro = vec3(0.0, 0.0, -3.0 + t);
    vec3 rd = normalize(vec3(uv, 1.0));
    float d = 0.0;
    float acc = 0.0;
    for(int i = 0; i < 40; i++) {
        vec3 p = ro + rd * d;
        p = mod(p, depth) - depth * 0.5;
        float id = length(floor(p / (depth / gridScale)));
        float box = length(max(abs(p) - 0.3, 0.0)) - 0.05;
        float dist = box;
        d += dist * 0.7;
        if(dist < 0.001 || d > 15.0) break;
        acc += (1.0 - clamp(dist, 0.0, 1.0)) * 0.05;
    }
    vec3 col = vec3(0.02) + accentColor.rgb * acc * glowIntensity;
    col = col / (1.0 + col);
    gl_FragColor = vec4(col, 1.0);
}