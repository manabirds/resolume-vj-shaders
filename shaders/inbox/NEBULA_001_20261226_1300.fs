/*{
  "ISFVSN": "2.0",
  "TYPE": "SOURCE",
  "DESCRIPTION": "Vast ionized gas clouds and shimmering stardust filaments billow across a deep cosmic canvas with glowing ionization rims.",
  "INPUTS": [
    { "NAME": "uSpeed", "TYPE": "float", "DEFAULT": 0.35, "MIN": 0.0, "MAX": 2.0 },
    { "NAME": "uScale", "TYPE": "float", "DEFAULT": 2.2, "MIN": 0.8, "MAX": 6.0 },
    { "NAME": "uDensity", "TYPE": "float", "DEFAULT": 1.3, "MIN": 0.4, "MAX": 2.5 },
    { "NAME": "uStarfield", "TYPE": "float", "DEFAULT": 0.6, "MIN": 0.0, "MAX": 1.5 },
    { "NAME": "uAudioLow", "TYPE": "float", "DEFAULT": 0.0, "MIN": 0.0, "MAX": 1.0 }
  ]
}*/
void main() {
    vec2 uv = (gl_FragCoord.xy - 0.5 * RENDERSIZE.xy) / min(RENDERSIZE.x, RENDERSIZE.y);
    uv *= uScale;
    
    float t = mod(TIME * uSpeed * 0.3, 8.0) * 0.78539816;
    vec2 tCircle = vec2(cos(t), sin(t));
    
    float bass = pow(clamp(uAudioLow, 0.0, 1.0), 2.5);
    
    // Pseudo FBM noise simulation for gas clouds
    vec2 q = uv + tCircle * 0.2;
    float f = 0.0;
    float amp = 0.5;
    for (int i = 0; i < 4; i++) {
        f += amp * sin(q.x * uDensity + q.y * uDensity);
        q = q * 2.0 + vec2(1.7, -2.3);
        amp *= 0.5;
    }
    
    float ridged = pow(1.0 - abs(f), 3.0);
    
    // Starfield hash
    vec2 stGrid = floor(uv * 40.0);
    float starHash = fract(sin(dot(stGrid, vec2(12.9898, 78.233))) * 43758.5453);
    float star = step(0.97, starHash) * uStarfield;
    star *= (0.5 + 0.5 * sin(t * 10.0 + starHash * 50.0));
    
    // Cosine palette for deep space nebula
    vec3 col = vec3(0.1, 0.05, 0.2) + vec3(0.3, 0.1, 0.5) * cos(6.2831853 * (ridged * 0.5 + vec3(0.0, 0.3, 0.6)));
    col += vec3(0.0, 0.7, 1.0) * ridged * (1.0 + bass * 1.5);
    col += vec3(1.0, 0.9, 0.8) * star;
    
    gl_FragColor = vec4(col, 1.0);
}
