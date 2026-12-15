/*{ "ISFVSN": "2.0", "INPUTS": [ { "NAME": "speed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.7, "MIN": 0.0, "MAX": 1.0 }, { "NAME": "scale", "TYPE": "float", "DEFAULT": 1.5, "MIN": 0.5, "MAX": 3.0 }, { "NAME": "glossiness", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 1.5 }, { "NAME": "popColor", "TYPE": "color", "DEFAULT": [1.0, 0.4, 0.7, 1.0] } ] }*/
void main() {
    vec2 p = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) * 0.785398;
    
    p *= scale;
    p.y -= sin(t * 2.0) * 0.1;
    
    // Cardioid heart SDF
    vec2 hp = p;
    hp.y -= sqrt(abs(hp.x)) * 0.5;
    float heart = length(hp) - 0.4;
    float hMask = smoothstep(0.02, 0.0, heart);
    
    vec2 normal = normalize(vec2(hp.x, hp.y + 0.2));
    vec2 lightDir = normalize(vec2(0.5, 0.8));
    float spec = pow(max(dot(normal, lightDir), 0.0), 8.0) * glossiness;
    
    vec3 col = popColor.rgb * hMask * (0.8 + spec);
    col += vec3(1.0, 1.0, 1.0) * hMask * spec * 2.0;
    
    float alpha = clamp(max(col.r, max(col.g, col.b)) * 1.3, 0.0, 1.0);
    gl_FragColor = vec4(col, alpha);
}
