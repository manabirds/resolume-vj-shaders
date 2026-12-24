/*{
  "ISFVSN": "2.0",
  "DESCRIPTION": "Futuristic Liquid Chrome & Mercury [Layer4]",
  "INPUTS": [
    { "NAME": "speed", "TYPE": "float", "DEFAULT": 0.8, "MIN": 0.0, "MAX": 3.0 },
    { "NAME": "viscosity", "TYPE": "float", "DEFAULT": 2.5, "MIN": 1.0, "MAX": 5.0 },
    { "NAME": "rainbowSheen", "TYPE": "float", "DEFAULT": 1.0, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "fresnelIntensity", "TYPE": "float", "DEFAULT": 1.2, "MIN": 0.2, "MAX": 2.5 },
    { "NAME": "hueShift", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 },
    { "NAME": "audioRipple", "TYPE": "float", "DEFAULT": 0.5, "MIN": 0.0, "MAX": 1.5 }
  ]
}*/
float heightField(vec2 p, float t, float rip) {
    vec2 q = p * 1.2;
    float h = sin(q.x * 2.0 + t) * cos(q.y * 2.0 + t * 0.7);
    q += vec2(sin(q.y * 3.0 + t), cos(q.x * 3.0 + t)) * 0.4;
    h += sin(q.x * 3.5 - t * 1.2) * cos(q.y * 3.5 + t);
    h += sin(length(p) * 8.0 - t * 3.0) * rip * 0.3;
    return h;
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    float t = mod(TIME * speed, 8.0) / 8.0 * 6.2831853;
    float ripple = pow(clamp(audioBass, 0.0, 1.0), 2.5) * audioRipple;

    vec2 p = uv * viscosity;
    vec2 eps = vec2(0.005, 0.0);
    float hC = heightField(p, t, ripple);
    float hR = heightField(p + eps.xy, t, ripple);
    float hT = heightField(p + eps.yx, t, ripple);
    vec3 norm = normalize(vec3(-(hR - hC) / eps.x, -(hT - hC) / eps.x, 0.8));

    vec3 view = vec3(0.0, 0.0, 1.0);
    vec3 ref = reflect(-view, norm);
    float fres = pow(1.0 - max(dot(norm, view), 0.0), 3.0) * fresnelIntensity;

    vec3 chrome = vec3(0.75, 0.78, 0.82) * (0.6 + 0.4 * ref.y);
    vec3 rainbow = 0.5 + 0.5 * cos(6.2831853 * (ref * 1.2 + vec3(0.0, 0.33, 0.67) + hueShift));
    vec3 spec = vec3(1.0) * pow(max(ref.z, 0.0), 32.0);

    vec3 col = mix(chrome, rainbow, rainbowSheen * 0.6) + spec + fres * rainbow;
    col *= smoothstep(1.3, 0.2, length(uv));
    gl_FragColor = vec4(clamp(col, 0.0, 1.0), 1.0);
}
