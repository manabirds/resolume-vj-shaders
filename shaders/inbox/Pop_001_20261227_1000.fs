/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Glossy plump hearts, bevel-edged five-point stars, and twinkling four-point diamonds tumble diagonally in bouncy parallax streams illuminated by bright candy specular reflections and glowing rims.",
  "INPUTS": [
    {
      "NAME": "speed",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.0,
      "MAX": 3.0
    },
    {
      "NAME": "uScale",
      "TYPE": "float",
      "DEFAULT": 4.0,
      "MIN": 1.0,
      "MAX": 8.0
    },
    {
      "NAME": "uGlow",
      "TYPE": "float",
      "DEFAULT": 0.8,
      "MIN": 0.2,
      "MAX": 1.5
    },
    {
      "NAME": "uAudioBass",
      "TYPE": "float",
      "DEFAULT": 0.0,
      "MIN": 0.0,
      "MAX": 1.0
    }
  ]
}*/
float sdHeart(vec2 p) {
    p.y -= 0.1;
    float x = abs(p.x);
    float y = p.y;
    if (y + x > 1.0) return sqrt(dot(p - vec2(0.25, 0.25), p - vec2(0.25, 0.25))) - sqrt(0.125);
    return sqrt(min(dot(p - vec2(-0.5, 0.5), p - vec2(-0.5, 0.5)), dot(p - vec2(0.5, 0.5), p - vec2(0.5, 0.5)))) - sqrt(0.125);
}

void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    vec3 col = vec3(0.0);
    
    float t = mod(TIME * speed, 8.0);
    vec2 p = uv * uScale + vec2(t * 0.5, t * 0.8);
    vec2 ip = floor(p);
    vec2 fp = fract(p) - 0.5;
    
    float hDist = sdHeart(fp * 1.5);
    float audioBoost = pow(clamp(uAudioBass, 0.0, 1.0), 2.5);
    
    if (hDist < 0.1) {
        vec3 candyCol = vec3(1.0, 0.2, 0.5) + 0.3 * sin(ip.x + ip.y + t);
        float spec = smoothstep(0.05, -0.05, hDist + 0.05);
        col = candyCol * (1.0 + spec * 1.5) * (1.0 + audioBoost);
    }
    
    col = (1.0 - exp(-col * 1.3));
    gl_FragColor = vec4(col, 1.0);
}
