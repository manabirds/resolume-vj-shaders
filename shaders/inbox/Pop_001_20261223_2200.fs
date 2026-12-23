/*{ "ISFVSN": "2.0", "TYPE": "FF_SOURCE", "DESCRIPTION": "Vibrant Pop Candy 3D Visual Loop", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 3.0, "MIN": 1.0, "MAX": 8.0 }, { "NAME": "glow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 2.0 }, { "NAME": "primaryColor", "TYPE": "color", "DEFAULT": [1.0, 0.2, 0.6, 1.0] } ] }*/
float sdHeart(vec2 p) {
    p.y -= 0.2;
    float x = abs(p.x);
    float y = p.y;
    if (y + x > 1.0) return sqrt(dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5))) - 0.5;
    return sqrt(min(dot(p - vec2(-0.5, 0.7), p - vec2(-0.5, 0.7)), dot(p - vec2(0.5, 0.7), p - vec2(0.5, 0.7)))) - 0.5;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * (6.2831853 / 8.0);
    vec2 tCircle = vec2(cos(t), sin(t));
    
    vec2 p = uv * scale;
    p += tCircle * 0.2;
    
    float d = sdHeart(p);
    float shape = smoothstep(0.05, 0.0, d);
    
    vec3 col = mix(vec3(0.05, 0.02, 0.1), primaryColor.rgb, shape);
    col += vec3(0.5, 0.8, 1.0) * pow(max(1.0 - abs(d), 0.0), 4.0) * glow;
    
    gl_FragColor = vec4(col, 1.0);
}
