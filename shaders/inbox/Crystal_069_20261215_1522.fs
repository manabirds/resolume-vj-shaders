/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.2, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "facetScale", "TYPE": "float", "DEFAULT": 4.0, "MIN": 1.0, "MAX": 10.0 }, { "NAME": "dispersion", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "gemColor", "TYPE": "color", "DEFAULT": [0.1, 0.8, 1.0, 1.0] } ] }*/
void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    vec2 st = p * facetScale + vec2(cos(t), sin(t)) * 0.2;
    vec2 ip = floor(st);
    vec2 fp = fract(st) - 0.5;
    
    float d = length(fp);
    float n = sin(ip.x * 12.9898 + ip.y * 78.233) * 43758.5453;
    float angle = fract(n) * 6.2831853 + t * 0.5;
    
    vec2 normal = vec2(cos(angle), sin(angle));
    float spec = pow(max(dot(fp, normal), 0.0), 4.0);
    float refractSplit = sin(d * 15.0 - t * 3.0 + n);
    
    vec3 col = gemColor.rgb * spec * 1.5;
    col += vec3(0.5 + 0.5 * sin(refractSplit * 3.14 + vec3(0.0, 2.0, 4.0))) * dispersion * (1.0 - d);
    col *= smoothstep(0.8, 0.2, length(p));
    
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
