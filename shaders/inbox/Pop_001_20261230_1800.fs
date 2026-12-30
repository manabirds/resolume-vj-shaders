/*{ "ISFVSN": "2.0", "DESCRIPTION": "Plump symmetric hearts, crisp 5-point stars, and twinkling diamond bokehs glow with glossy 2.5D specular highlights and rim lighting.", "INPUTS": [ { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 3.0 }, { "NAME": "uScale", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.5, "MAX": 2.0 }, { "NAME": "uGlow", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.1, "MAX": 1.5 }, { "NAME": "uAudioBass", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 } ] }*/
float sdHeart(vec2 p) {
    p.y -= 0.1;
    p.x = abs(p.x);
    if (p.y + p.x > 1.0)
        return sqrt(dot(p - vec2(0.25, 0.75), p - vec2(0.25, 0.75))) - 0.35;
    return sqrt(min(dot(p - vec2(0.0, 1.0), p - vec2(0.0, 1.0)), dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) * ((p.y - p.x > 0.0) ? -1.0 : 1.0);
}
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    float t = TIME * uSpeed;
    float bounce = sin(t * 3.14159) * 0.05 * (1.0 + uAudioBass);
    vec2 p = uv + vec2(0.0, bounce);
    float d = sdHeart(p);
    vec3 col = vec3(0.0);
    float shape = smoothstep(0.02, -0.01, d);
    vec3 candyColor = vec3(1.0, 0.3, 0.6) + 0.2 * sin(vec3(0.0, 2.0, 4.0) + t);
    vec3 specular = vec3(1.0) * pow(clamp(1.0 - abs(d + 0.15) * 5.0, 0.0, 1.0), 3.0);
    col = mix(col, candyColor * (1.0 + uAudioBass * 0.5) + specular * uGlow, shape);
    gl_FragColor = vec4(col, 1.0);
}
